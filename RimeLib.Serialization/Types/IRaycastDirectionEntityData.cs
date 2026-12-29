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
	/// RaycastDirectionEntityData, declared in Casablanca, Contact, Excalibur, Glacier, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Excalibur, Glacier, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IRaycastDirectionEntityData :
		IEntityData
	{
		/// <remarks>
		/// Attach: 'EntityAttachData' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IEntityAttachData? Attach
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in Casablanca, Contact, Excalibur, Glacier, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Excalibur, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Contact, Excalibur, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayHorizontalAngle: 'Float32' in Casablanca, Contact, Glacier, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, Glacier, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float RayHorizontalAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayVerticalAngle: 'Float32' in Casablanca, Contact, Glacier, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Contact, Glacier, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float RayVerticalAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayDistance: 'Float32' in Casablanca, Contact, Excalibur, Glacier, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Excalibur, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: 10.0 in Casablanca, Contact, Excalibur, Glacier, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float RayDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContinuousUpdate: 'Boolean' in Casablanca, Contact, Glacier, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Contact, Glacier, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool ContinuousUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockHorizontalRotation: 'Boolean' in Casablanca, Contact, Glacier, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Contact, Glacier, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool LockHorizontalRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockVerticalRotation: 'Boolean' in Casablanca, Contact, Glacier, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Contact, Glacier, Incom, Kingston, PVZGW2, PVZGW3, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool LockVerticalRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightOffset: 'Float32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Roboto.<br/>
		/// </remarks>
		float HeightOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrontOffset: 'Float32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Roboto.<br/>
		/// </remarks>
		float FrontOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedDeltaFactor: 'Float32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Roboto.<br/>
		/// </remarks>
		float SpeedDeltaFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalAngle: 'Float32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Roboto.<br/>
		/// </remarks>
		float HorizontalAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalAngle: 'Float32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Roboto.<br/>
		/// </remarks>
		float VerticalAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ApplyRaceModifications: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool ApplyRaceModifications
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
