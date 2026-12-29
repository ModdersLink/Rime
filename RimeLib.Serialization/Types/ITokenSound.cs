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
	/// TokenSound, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface ITokenSound :
		ITokenStateItem_Client
	{
		/// <remarks>
		/// SoundEffect: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? SoundEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AudibleTo: 'TokenIconShowType' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		TokenIconShowType AudibleTo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
