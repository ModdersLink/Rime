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
	/// CombinedBehavioralSoundLocatorEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface ICombinedBehavioralSoundLocatorEntityData :
		IBehavioralSoundLocatorEntityData
	{
		/// <remarks>
		/// LocatorTransforms: 'LocatorTransformData[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		new IList<ILocatorTransformData> LocatorTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
