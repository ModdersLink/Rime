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
	/// TargetTrackerEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface ITargetTrackerEntityData :
		IEntityData
	{
		/// <remarks>
		/// TrackingEnabled: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: true in Roboto.<br/>
		/// </remarks>
		bool TrackingEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CopVisionZones: 'CopVisionZonesAsset' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		ICopVisionZonesAsset? CopVisionZones
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
