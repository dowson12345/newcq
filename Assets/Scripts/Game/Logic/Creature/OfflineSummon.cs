using System.Collections.Generic;
using UnityEngine;

namespace NewCq
{
    internal sealed partial class PlayerActor
    {
        sealed partial class OfflineEncounter
        {
            Monster pet;
            float retryAt, petSwing;
            int petNext, petFace;
            Vector2 petPosition;
            bool following;
            GridMotion petMotion;
            const float PetStepTime = .4f;
            const int FollowStart = 4, FollowStop = 2;
            float lastOwnerMove;
            int ownerCell;
            const int CombatRadius = 3;

            void ClearSummon()
            {
                if (pet == null) return;
                pet.View.Visible = false;
                pet.View.Dispose();
                pet = null;
            }

            void Summon(Catalog.Row row)
            {
                // Base forms from the monster table; skill IDs are not monster IDs.
                if (row.id != 3012 && row.id != 3013) return;
                var stats = Catalog.Find("monster", row.id == 3012 ? 9960010u : 9960005u);
                if (stats == null) return;
                ClearSummon();
                pet = new Monster { Stats = stats, Life = stats.hp, View = player.views.Summon() };
                pet.View.Tint = row.id == 3012 ? new Color(.45f, 1f, .8f) : new Color(1f, .75f, .25f);
                pet.View.SetHealth(pet.Life, stats.hp);
                pet.NextHit = Time.time + .2f;
                PlaceNewPet();
                pet.View.Draw(petPosition, petFace, 0);
            }

            void PlaceNewPet()
            {
                pet.Cell = move.Cell;
                for (int dy = -1; dy <= 1 && pet.Cell == move.Cell; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int cell = move.Cell + dx + dy * Width;
                    if (!map.Grid.CanStep(move.Cell % Width, move.Cell / Width, dx, dy) || Occupied(cell)) continue;
                    pet.Cell = cell;
                    break;
                }
                petNext = pet.Cell;
                petPosition = map.Point(pet.Cell);
                petMotion = default;
                following = false;
                ownerCell = move.Cell;
                lastOwnerMove = Time.time;
                petFace = move.Direction;
                retryAt = petSwing = 0;
            }

            bool PetInRange(int cell, int goal, int range) =>
                cell != goal && Distance(cell, goal) <= range && Aligned(cell, goal);

            // Search only within the leash. Unlike a path to the enemy's own cell,
            // this stops at a clear firing position and avoids live actors and portals.
            int PetStepToward(int goal, int range)
            {
                var seen = new HashSet<int> { pet.Cell };
                var open = new Queue<(int cell, int first)>();
                open.Enqueue((pet.Cell, pet.Cell));
                while (open.Count != 0)
                {
                    var (cell, first) = open.Dequeue();
                    for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int next = cell + dx + dy * Width;
                        if (!map.Grid.CanStep(cell % Width, cell / Width, dx, dy) ||
                            Distance(move.Cell, next) > CombatRadius || !seen.Add(next) ||
                            next == move.Cell || Occupied(next)) continue;
                        int step = cell == pet.Cell ? next : first;
                        if (PetInRange(next, goal, range)) return step;
                        open.Enqueue((next, step));
                    }
                }
                return pet.Cell;
            }

            void ChoosePetStep(float now)
            {
                int distance = Distance(move.Cell, pet.Cell);
                // Small corrections around the owner should not restart a stopped pet.
                following = distance >= FollowStart || (following && distance > FollowStop);
                bool blocked = Occupied(pet.Cell) || distance == 0;
                bool settled = now - lastOwnerMove >= .5f;
                var enemy = !following && settled && target != null && target.Life > 0 &&
                    Distance(move.Cell, target.Cell) <= CombatRadius ? target : null;
                if (enemy != null && !blocked && PetInRange(pet.Cell, enemy.Cell, pet.Stats.range))
                {
                    petFace = PlayerGridMoveCtrl.Facing(map.Point(enemy.Cell) - petPosition);
                    if (now >= pet.NextHit)
                    {
                        pet.NextHit = now + pet.Stats.intervalMs * .001f;
                        petSwing = now + .4f;
                        Damage(enemy, SkillDamage.MonsterAttack(pet.Stats, enemy.Stats.defense, null));
                        player.dirty = true;
                    }
                    return;
                }
                if (following)
                {
                    var path = map.Grid.Path(pet.Cell, move.Cell, Occupied);
                    if (path.Count > 1) petNext = path.Peek();
                }
                else if (enemy != null) petNext = PetStepToward(enemy.Cell, pet.Stats.range);
                else if (blocked && settled) petNext = PetStepToward(move.Cell, 1);
                else return;
                if (petNext == pet.Cell) retryAt = now + .3f;
                else petFace = PlayerGridMoveCtrl.Facing(map.Point(petNext) - petPosition);
            }

            void TickSummon(float now)
            {
                if (pet == null) return;
                if (ownerCell != move.Cell || move.Position != map.Point(move.Cell))
                {
                    ownerCell = move.Cell;
                    lastOwnerMove = now;
                }
                // Decide only at cell centers. The pet uses the player's grid clock at a slower pace.
                if (petNext == pet.Cell && now >= petSwing && now >= retryAt) ChoosePetStep(now);
                bool walking = petNext != pet.Cell;
                if (walking)
                {
                    Vector2 end = map.Point(petNext);
                    float dt = Mathf.Min(Time.deltaTime, .1f) * (GridMotion.StepTime / PetStepTime);
                    petPosition = petMotion.Advance(petPosition, end, dt);
                    if (petPosition == end) pet.Cell = petNext;
                }
                else petMotion = default;
                pet.View.Draw(petPosition, petFace, now < petSwing ? 2 : walking ? 1 : 0);
            }
        }
    }
}
