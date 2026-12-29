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
	/// SpatialAmbientAction, declared in Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface ISpatialAmbientAction :
		IAmbientAction
	{
		/// <summary>
		/// The type of SpatialAmbientAction.MoverTuneOverride, which differs between games.
		/// </summary>
		/// <remarks>
		/// IMoverTuneOverrideProvider?: 'MoverTuneOverrideProvider' from Contact.<br/>
		/// IMoverTuneOverride?: 'MoverTuneOverride' from DAI.<br/>
		/// </remarks>
		public union MoverTuneOverrideUnion(IMoverTuneOverrideProvider?, IMoverTuneOverride?);

		/// <remarks>
		/// SpatialFeature: 'Int32' in Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Morrison.<br/>
		/// Default: 0 in Contact, DAI, Morrison.<br/>
		/// </remarks>
		int SpatialFeature
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Props: 'Int32[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<int> Props
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementActingRef: 'AmbientActingReference' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IAmbientActingReference? MovementActingRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoverTuneOverride: 'MoverTuneOverrideProvider' in Contact, 'MoverTuneOverride' in DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		MoverTuneOverrideUnion MoverTuneOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetBackDistance: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: -1.0 in Contact, Morrison.<br/>
		/// </remarks>
		new float SetBackDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedStopDistance: 'Float32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 0.1 in Contact, Morrison.<br/>
		/// </remarks>
		new float AllowedStopDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PauseWhenBlockedByCharacter: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool PauseWhenBlockedByCharacter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MovementState: 'CSMStateReference' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ICSMStateReference? MovementState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
