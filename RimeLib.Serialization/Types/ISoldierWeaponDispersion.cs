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
	/// SoldierWeaponDispersion, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface ISoldierWeaponDispersion
	{
		/// <remarks>
		/// StandDispersion: 'FiringDispersionData' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// Default: { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0 } in NFS12, Venice.<br/>
		/// </remarks>
		IFiringDispersionData StandDispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrouchDispersion: 'FiringDispersionData' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// Default: { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0 } in NFS12, Venice.<br/>
		/// </remarks>
		IFiringDispersionData CrouchDispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProneDispersion: 'FiringDispersionData' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// Default: { MinAngle: 0.0, MaxAngle: 0.0, IncreasePerShot: 0.0, DecreasePerSecond: 5.0 } in NFS12, Venice.<br/>
		/// </remarks>
		IFiringDispersionData ProneDispersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpDispersionAngle: 'Float32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 0.0 in NFS12, Venice.<br/>
		/// </remarks>
		float JumpDispersionAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProneTransitionDispersionAngle: 'Float32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 0.0 in NFS12, Venice.<br/>
		/// </remarks>
		float ProneTransitionDispersionAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveDispersionAngle: 'Float32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 0.0 in NFS12, Venice.<br/>
		/// </remarks>
		float MoveDispersionAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveZoomedDispersionAngle: 'Float32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 0.0 in NFS12, Venice.<br/>
		/// </remarks>
		float MoveZoomedDispersionAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecreasePerSecond: 'Float32' in MOHW, NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW, NFS12, Venice.<br/>
		/// Default: 5.0 in NFS12, Venice.<br/>
		/// </remarks>
		float DecreasePerSecond
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
