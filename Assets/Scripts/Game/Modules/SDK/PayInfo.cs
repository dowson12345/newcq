using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PayInfo
{
    /// <summary>
    /// 商品名称
    /// 10元宝
    /// </summary>
    public string ProductName { get; set; }
    /// <summary>
    /// 商品id
    /// </summary>
    public string ProductID { get; set; }
    /// <summary>
    /// CP订单号
    /// </summary>
    public string OrderID { get; set; }
    /// <summary>
    /// 商品描述
    /// </summary>
    public string ProductDesc { get; set; }
    /// <summary>
    /// 商品价格，单位：分,不带小数点
    /// </summary>
    public int ProductPrice { get; set; }
    /// <summary>
    /// 商品购买数量
    /// </summary>
    public int ProductNumber { get; set; }
    /// <summary>
    /// 扩展参数
    /// </summary>
    public string Extra { get; set; } = "0";
    /// <summary>
    /// 角色id
    /// </summary>
    public string RoleID { get; set; }
    /// <summary>
    /// 角色名称
    /// </summary>
    public string RoleName { get; set; }
    /// <summary>
    /// RoleLevel
    /// </summary>
    public string RoleLevel { get; set; }
    /// <summary>
    /// 服务器id
    /// </summary>
    public string ServerID { get; set; }
    /// <summary>
    /// 服务器名称
    /// </summary>
    public string ServerName { get; set; }

}
