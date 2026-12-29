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
	/// AnimationTelemetryEntityData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IAnimationTelemetryEntityData :
		IEntityData
	{
		/// <remarks>
		/// AnimationTelemetryPointerAsset: 'AntRef' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Talladega.<br/>
		/// </remarks>
		IAntRef AnimationTelemetryPointerAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
