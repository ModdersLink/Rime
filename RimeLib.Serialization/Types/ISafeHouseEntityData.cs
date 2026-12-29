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
	/// SafeHouseEntityData, declared in Excalibur, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Jupiter.<br/>
	/// Default of CollectableEntityData.CollectableType: 9 in Excalibur.<br/>
	/// Default of CollectableEntityData.MiniMapPoiType: 15 in Excalibur.<br/>
	/// </remarks>
	public interface ISafeHouseEntityData :
		ICollectableEntityData,
		IEntityData
	{
		/// <remarks>
		/// SafeHouseAsset: 'SafeHouseAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ISafeHouseAsset? SafeHouseAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntityName: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "" in Jupiter.<br/>
		/// </remarks>
		new string EntityName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntranceSequenceLocation: 'LinearTransform' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Jupiter.<br/>
		/// </remarks>
		ILinearTransform EntranceSequenceLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitSequenceLocation: 'LinearTransform' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Jupiter.<br/>
		/// </remarks>
		ILinearTransform ExitSequenceLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntranceSequence: 'LocatorStateSequenceBlueprint' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		ILocatorStateSequenceBlueprint? EntranceSequence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitSequence: 'LocatorStateSequenceBlueprint' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		ILocatorStateSequenceBlueprint? ExitSequence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Locked: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: false in Jupiter.<br/>
		/// </remarks>
		bool Locked
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: true in Jupiter.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
