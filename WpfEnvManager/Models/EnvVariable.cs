using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfEnvManager.Services;
using WpfEnvManager.ViewModels;

namespace WpfEnvManager.Models;

public class EnvVariable
{
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
}

