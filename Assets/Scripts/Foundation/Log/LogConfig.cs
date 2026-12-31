using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LogConfig
{
    public bool showInfo;
    public bool showWarning;
    public bool showError;
    public bool showTodo;
    public static LogConfig Default => new LogConfig { showInfo = true, showWarning = true, showError = true, showTodo = true };
}
