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
	/// InstantActionModeListInformationAsset, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// </remarks>
	public interface IInstantActionModeListInformationAsset :
		IAsset
	{
		/// <remarks>
		/// Modes: 'InstantActionModeInformationAsset[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<IInstantActionModeInformationAsset?> Modes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
