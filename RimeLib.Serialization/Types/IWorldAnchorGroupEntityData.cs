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
	/// WorldAnchorGroupEntityData, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface IWorldAnchorGroupEntityData :
		ISpatialEntityData
	{
		/// <summary>
		/// The type of WorldAnchorGroupEntityData.VolumeRegistrationEntities, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IGuidList&gt;: 'GuidList[]' from Beyond, Morrison.<br/>
		/// IList&lt;I_type_0xca664ece&gt;: '_type_0xca664ece[]' from Glacier.<br/>
		/// </remarks>
		public union VolumeRegistrationEntitiesUnion(IList<IGuidList>, IList<I_type_0xca664ece>);

		/// <remarks>
		/// Bounds: 'Vec4' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Beyond, Morrison, { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec4 Bounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TagComboLibrary: 'AnchorTagCombo[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<IAnchorTagCombo> TagComboLibrary
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transforms: 'AnchorTransform[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<IAnchorTransform> Transforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumeRegistrationEntities: 'GuidList[]' in Beyond, Morrison, '_type_0xca664ece[]' in Glacier.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		VolumeRegistrationEntitiesUnion VolumeRegistrationEntities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Groups: 'TagAnchorGroup[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<ITagAnchorGroup> Groups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorCollections: 'AnchorCollectionDefinition[]' in Beyond, Glacier, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		IList<IAnchorCollectionDefinition> AnchorCollections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupEntId: 'UInt64' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		ulong GroupEntId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MustRegister: 'Boolean' in Beyond, Glacier, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison, Blittable in Glacier.<br/>
		/// Default: false in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		bool MustRegister
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
