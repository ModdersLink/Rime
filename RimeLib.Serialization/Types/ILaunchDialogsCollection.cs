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
	/// LaunchDialogsCollection, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ILaunchDialogsCollection :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Dialogs: 'LaunchDialog[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ILaunchDialog> Dialogs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
