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
	/// EcsSystemSettings, declared in FC25, Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Madden25.<br/>
	/// </remarks>
	public interface IEcsSystemSettings :
		ISystemSettings
	{
		/// <remarks>
		/// EcsSystemAssets: 'EcsSystemAsset[]' in FC25, Madden25.<br/>
		/// Flags: none in FC25, Madden25.<br/>
		/// </remarks>
		IList<IEcsSystemAsset?> EcsSystemAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
