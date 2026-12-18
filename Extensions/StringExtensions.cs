using static Rename.AddonModules.Extensions.RangeExtensions;
namespace Rename.AddonModules.Extensions
{
	 static class StringExtensions
	{
		extension(string s)
		{
			internal string SubString(int start, int end) => s[start..end];
			internal string SubStringExclusive(int start, int end) => s[ExclusiveRange(start, end)];
			internal string SubStringInclusive(int start, int end) => s[InclusiveRange(start, end)];
		}
	}
}