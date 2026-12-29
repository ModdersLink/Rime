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
	/// DiceProfileOptionsAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceProfileOptionsAsset :
		IProfileOptionsAsset
	{
		/// <remarks>
		/// Upgrades: 'DiceProfileOptionsUpgrade[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDiceProfileOptionsUpgrade> Upgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// versions: 'DiceProfileOptionsVersion[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IDiceProfileOptionsVersion> versions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VersionProfileOption: 'ProfileOptionDataInt' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IProfileOptionDataInt? VersionProfileOption
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
