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
	/// InterdictionFieldLocatorEntityData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IInterdictionFieldLocatorEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 1 in Pamplona.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldRegionWeights: 'Float32[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<float> FieldRegionWeights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackRadius: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 5.0 in Pamplona.<br/>
		/// </remarks>
		float FallbackRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Conditions: 'InterdictionFieldLocatorCondition[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IInterdictionFieldLocatorCondition?> Conditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlacementBehavior: 'InterdictionFieldLocatorPlacementBehavior' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		InterdictionFieldLocatorPlacementBehavior PlacementBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChanceToNotFire: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0.0 in Pamplona.<br/>
		/// </remarks>
		float ChanceToNotFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapToGround: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: true in Pamplona.<br/>
		/// </remarks>
		bool SnapToGround
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireOnce: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: true in Pamplona.<br/>
		/// </remarks>
		bool FireOnce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
