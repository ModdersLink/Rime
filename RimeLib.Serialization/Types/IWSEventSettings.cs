///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// WSEventSettings, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IWSEventSettings :
		IAsset
	{
		/// <remarks>
		/// StatEventBlacklist: 'CString[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<string> StatEventBlacklist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatsEventWhitelist: 'CString[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<string> StatsEventWhitelist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityAffectEventBlacklist: 'CString[]' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		IList<string> AbilityAffectEventBlacklist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
