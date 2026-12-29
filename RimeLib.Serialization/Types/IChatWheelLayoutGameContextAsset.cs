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
	/// ChatWheelLayoutGameContextAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IChatWheelLayoutGameContextAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Messages: 'ChatWheelGameContextMessageAsset[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IChatWheelGameContextMessageAsset?> Messages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
