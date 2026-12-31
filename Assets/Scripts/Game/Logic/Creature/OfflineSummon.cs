using System.Collections.Generic;
using UnityEngine;

namespace NewCq
{
    internal sealed partial class OfflineEncounter
    {
        Monster pet;
        Vector2 petPosition;
        float retryAt;
        float petSwing;
        int petNext;
        int petFace;
        bool following;
        GridMotion petMotion;
        const float PetStepTime = .4f;
        float lastOwnerMove;
        const int FollowStart = 4;
        const int FollowStop = 2;
        int ownerCell;
        const int CombatRadius = 3;

        void ClearSummon()
        {
            if (pet == null)
            {
                return;
            }
            pet.View.Visible = false;
            pet.View.Dispose();
            pet = null;
        }

        void Summon(SkillConfig row)
        {
            MonsterConfig stats = MonsterConfig.Find(row.summonId);
            if (stats == null)
            {
                return;
            }
            ClearSummon();
            pet = new Monster(stats, summon: true);
            // The two base monster forms have different summon tints.
            if (row.summonId == 9960010u)
            {
                pet.View.Tint = new Color(.45f, 1f, .8f);
            }
            else
            {
                pet.View.Tint = new Color(1f, .75f, .25f);
            }
            PlaceNewPet();
            pet.View.Draw(petPosition, petFace, 0);
        }

        void PlaceNewPet()
        {
            pet.Cell = move.Cell;
            for (int dy = -1; dy <= 1 && pet.Cell == move.Cell; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    int cell = move.Cell + dx + dy * Width;
                    if (!map.Grid.CanStep(move.Cell % Width, move.Cell / Width, dx, dy))
                    {
                        continue;
                    }
                    if (Occupied(cell))
                    {
                        continue;
                    }
                    pet.Cell = cell;
                    break;
                }
            }
            petNext = pet.Cell;
            petPosition = map.Point(pet.Cell);
            petMotion = default(GridMotion);
            following = false;
            ownerCell = move.Cell;
            lastOwnerMove = Time.time;
            petFace = move.Direction;
            retryAt = 0;
            petSwing = 0;
        }

        bool PetInRange(int cell, int goal, int range)
        {
            if (cell == goal || area.Distance(cell, goal) > range)
            {
                return false;
            }
            return area.Aligned(cell, goal);
        }

        // Search only within the leash. Unlike a path to the enemy's own cell,
        // this stops at a clear firing position and avoids live actors and portals.
        int PetStepToward(int goal, int range)
        {
            Dictionary<int, int> firstStep = new Dictionary<int, int>();
            Queue<int> open = new Queue<int>();
            firstStep.Add(pet.Cell, pet.Cell);
            open.Enqueue(pet.Cell);
            while (open.Count != 0)
            {
                int cell = open.Dequeue();
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int next = cell + dx + dy * Width;
                        if (!map.Grid.CanStep(cell % Width, cell / Width, dx, dy))
                        {
                            continue;
                        }
                        if (area.Distance(move.Cell, next) > CombatRadius)
                        {
                            continue;
                        }
                        if (next == move.Cell || firstStep.ContainsKey(next))
                        {
                            continue;
                        }
                        if (Occupied(next))
                        {
                            continue;
                        }
                        int step = cell == pet.Cell ? next : firstStep[cell];
                        firstStep.Add(next, step);
                        if (PetInRange(next, goal, range))
                        {
                            return step;
                        }
                        open.Enqueue(next);
                    }
                }
            }
            return pet.Cell;
        }

        void ChoosePetStep(float now)
        {
            int distance = area.Distance(move.Cell, pet.Cell);
            // Small corrections around the owner should not restart a stopped pet.
            following = distance >= FollowStart || (following && distance > FollowStop);
            bool blocked = Occupied(pet.Cell) || distance == 0;
            bool settled = now - lastOwnerMove >= .5f;
            Monster enemy = null;
            if (!following && settled && target != null && target.Life > 0 &&
            area.Distance(move.Cell, target.Cell) <= CombatRadius)
            {
                enemy = target;
            }
            if (enemy != null && !blocked && PetInRange(pet.Cell, enemy.Cell, pet.Stats.range))
            {
                Vector2 point = map.Point(enemy.Cell);
                petFace = PlayerGridMoveCtrl.Facing(point - petPosition);
                if (now >= pet.NextHit)
                {
                    pet.StartAttack();
                    petSwing = now + .4f;
                    SkillDamage damage = SkillDamage.MonsterAttack(pet.Stats, enemy.Stats.defense, null);
                    Damage(enemy, damage);
                    player.MarkDirty();
                }
                return;
            }
            if (following)
            {
                Queue<int> path = map.Grid.Path(pet.Cell, move.Cell, Occupied);
                if (path.Count > 1)
                {
                    petNext = path.Peek();
                }
            }
            else if (enemy != null)
            {
                petNext = PetStepToward(enemy.Cell, pet.Stats.range);
            }
            else if (blocked && settled)
            {
                petNext = PetStepToward(move.Cell, 1);
            }
            else
            {
                return;
            }
            if (petNext == pet.Cell)
            {
                retryAt = now + .3f;
            }
            else
            {
                Vector2 point = map.Point(petNext);
                petFace = PlayerGridMoveCtrl.Facing(point - petPosition);
            }
        }

        void TickSummon(float now)
        {
            if (pet == null)
            {
                return;
            }
            if (ownerCell != move.Cell || move.Position != map.Point(move.Cell))
            {
                ownerCell = move.Cell;
                lastOwnerMove = now;
            }
            // Decide only at cell centers. The pet uses the player's grid clock at a slower pace.
            if (petNext == pet.Cell && now >= petSwing && now >= retryAt)
            {
                ChoosePetStep(now);
            }
            bool walking = petNext != pet.Cell;
            if (walking)
            {
                Vector2 end = map.Point(petNext);
                float dt = Mathf.Min(Time.deltaTime, .1f) * (GridMotion.StepTime / PetStepTime);
                petPosition = petMotion.Advance(petPosition, end, dt);
                if (petPosition == end)
                {
                    pet.Cell = petNext;
                }
            }
            else
            {
                petMotion = default(GridMotion);
            }
            int action = walking ? 1 : 0;
            if (now < petSwing)
            {
                action = 2;
            }
            pet.View.Draw(petPosition, petFace, action);
        }
    }
}
