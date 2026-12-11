using System.Reflection;
using ClassIsland;

[assembly: AssemblyVersion(GitInfo.Tag)]
[assembly: AssemblyInformationalVersion($"{GitInfo.Tag}+{GitInfo.CommitHash}")]
[assembly: AssemblyTitle("HiPhanes")]
[assembly: AssemblyProduct("HiPhanes")]
