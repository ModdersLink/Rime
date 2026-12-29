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
	/// RaceWheelComponentData, declared in Excalibur, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface IRaceWheelComponentData :
		IGameComponentData,
		IPartComponentData
	{
		/// <summary>
		/// The type of RaceWheelComponentData.Config, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRaceWheelConfigData?: 'RaceWheelConfigData' from Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// IWheelConfigData?: 'WheelConfigData' from NFS12.<br/>
		/// </remarks>
		public union ConfigUnion(IRaceWheelConfigData?, IWheelConfigData?);

		/// <remarks>
		/// Config: 'RaceWheelConfigData' in Excalibur, Genesis, Jupiter, Roboto, 'WheelConfigData' in NFS12.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		ConfigUnion Config
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsType: 'WheelPhysicsType' in Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter, none in NFS12.<br/>
		/// Default: 0 in Jupiter, NFS12.<br/>
		/// </remarks>
		WheelPhysicsType PhysicsType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectClampVelocity: 'Float32' in Jupiter, NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter, NFS12.<br/>
		/// Default: 0.0 in Jupiter, NFS12.<br/>
		/// </remarks>
		float EffectClampVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RimRadius: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0.3 in Jupiter.<br/>
		/// </remarks>
		float RimRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RimOffset: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 0.15 in Jupiter.<br/>
		/// </remarks>
		float RimOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RimSpokeCount: 'Int32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 5 in Jupiter.<br/>
		/// </remarks>
		int RimSpokeCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
