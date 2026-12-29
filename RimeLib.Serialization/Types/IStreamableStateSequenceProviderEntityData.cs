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
	/// StreamableStateSequenceProviderEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IStreamableStateSequenceProviderEntityData :
		IStateSequenceProviderEntityData
	{
		/// <remarks>
		/// SequenceBundleId: 'BlueprintBundleId' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Id: 0 } in Roboto.<br/>
		/// </remarks>
		IBlueprintBundleId SequenceBundleId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Roboto.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BundleGroup: 'SpatialStateSequenceInstanceGroup' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		SpatialStateSequenceInstanceGroup BundleGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoLoad: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool AutoLoad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
