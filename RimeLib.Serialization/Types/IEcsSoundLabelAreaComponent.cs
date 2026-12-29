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
	/// EcsSoundLabelAreaComponent, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IEcsSoundLabelAreaComponent :
		IEcsComponent
	{
		/// <remarks>
		/// VolumeShapes: 'SoundLabelVolumeShape[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ISoundLabelVolumeShape> VolumeShapes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Label: 'SoundLabel' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISoundLabel? Label
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
