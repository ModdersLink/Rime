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
	/// GenericWorldAsset, declared in FC25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Morrison.<br/>
	/// </remarks>
	public interface IGenericWorldAsset :
		IAntAsset
	{
		/// <remarks>
		/// ExtentMin: 'Vec3' in FC25, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: { x: -1000.0, y: -1000.0, z: -1000.0 } in FC25, Morrison.<br/>
		/// </remarks>
		IVec3 ExtentMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtentMax: 'Vec3' in FC25, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: { x: 1000.0, y: 1000.0, z: 1000.0 } in FC25, Morrison.<br/>
		/// </remarks>
		IVec3 ExtentMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gravity: 'Vec3' in FC25, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: { x: 0.0, y: -9.80665, z: 0.0 } in FC25, Morrison.<br/>
		/// </remarks>
		IVec3 Gravity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxIslands: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 1 in FC25, Morrison.<br/>
		/// </remarks>
		uint MaxIslands
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCharacters: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 8 in FC25, Morrison.<br/>
		/// </remarks>
		uint MaxCharacters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxParts: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 200 in FC25, Morrison.<br/>
		/// </remarks>
		uint MaxParts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxJoints: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 100 in FC25, Morrison.<br/>
		/// </remarks>
		uint MaxJoints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDrives: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 100 in FC25, Morrison.<br/>
		/// </remarks>
		uint MaxDrives
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxContacts: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 1000 in FC25, Morrison.<br/>
		/// </remarks>
		uint MaxContacts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxClumps: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 8 in FC25, Morrison.<br/>
		/// </remarks>
		uint MaxClumps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPairs: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 500 in FC25, Morrison.<br/>
		/// </remarks>
		uint MaxPairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinPadding: 'Float32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 0.1 in FC25, Morrison.<br/>
		/// </remarks>
		float MinPadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistencePadding: 'Float32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 0.0 in FC25, Morrison.<br/>
		/// </remarks>
		float PersistencePadding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCoolDownInSecs: 'Float32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 0.3 in FC25, Morrison.<br/>
		/// </remarks>
		float MaxCoolDownInSecs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivationEnergyThreshold: 'Float32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 0.2 in FC25, Morrison.<br/>
		/// </remarks>
		float ActivationEnergyThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoolingEnergyTolerance: 'Float32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 0.1 in FC25, Morrison.<br/>
		/// </remarks>
		float CoolingEnergyTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxActivationDepth: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 100 in FC25, Morrison.<br/>
		/// </remarks>
		uint MaxActivationDepth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxIterations: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 20 in FC25, Morrison.<br/>
		/// </remarks>
		uint MaxIterations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPenetrationIterations: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 20 in FC25, Morrison.<br/>
		/// </remarks>
		uint MaxPenetrationIterations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumSubsteps: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 1 in FC25, Morrison.<br/>
		/// </remarks>
		uint NumSubsteps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTaskWidthCG: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 4 in FC25, Morrison.<br/>
		/// </remarks>
		uint MaxTaskWidthCG
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPairsPerPipelineCG: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 8192 in FC25, Morrison.<br/>
		/// </remarks>
		uint MaxPairsPerPipelineCG
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxConcurrentPipelinesCG: 'UInt32' in FC25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison.<br/>
		/// Default: 2 in FC25, Morrison.<br/>
		/// </remarks>
		uint MaxConcurrentPipelinesCG
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
