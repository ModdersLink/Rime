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
	/// AudioTag, declared in Dingo, Dingo_1.0.32.5, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IAudioTag :
		IDataContainerPolicyAsset,
		IMonitoredTag
	{
		/// <remarks>
		/// AudioTagInput: 'PointerAsset' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IPointerAsset? AudioTagInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnumerationValueRef: 'AntAsset' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IAntAsset? EnumerationValueRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
