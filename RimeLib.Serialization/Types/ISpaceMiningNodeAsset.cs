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
	/// SpaceMiningNodeAsset, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ISpaceMiningNodeAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// AngleMax: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 60.0 in Contact.<br/>
		/// </remarks>
		float AngleMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FalloffCurve: 'SplineCurve' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { XValues0: { x: 0.0, y: 0.25, z: 0.5, w: 0.75 }, XValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, XValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues0: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, YValues3: { x: 0.0, y: 1.0, z: 0.0, w: 0.0 }, GValues0: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues1: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues2: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues3: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues4: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, GValues5: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, SplineType: 5 } in Contact.<br/>
		/// </remarks>
		ISplineCurve FalloffCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Materials: 'SpaceMiningMaterial[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ISpaceMiningMaterial> Materials
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
