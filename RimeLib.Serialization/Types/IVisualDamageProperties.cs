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
	/// VisualDamageProperties, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IVisualDamageProperties :
		IAsset
	{
		/// <remarks>
		/// Scratches: 'ImpactProperties' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Sharpness: 0.25, MinDamage: 0.0, MaxRadius: 2.0, MaxDepth: 3.0, MaxDamage: 15.0, MinDepth: 0.5, MinRadius: 0.5 } in Excalibur, { MinDamage: 0.0, MaxDamage: 15.0, MinDepth: 0.5, MaxDepth: 3.0, MinRadius: 0.5, MaxRadius: 2.0, Sharpness: 0.25 } in Genesis, Jupiter, { MaxDamage: 15.0, MaxDepth: 3.0, MinRadius: 0.5, Sharpness: 0.25, MinDepth: 0.5, MaxRadius: 2.0, MinDamage: 0.0 } in Roboto.<br/>
		/// </remarks>
		IImpactProperties Scratches
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Deformation: 'ImpactProperties' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Sharpness: 0.25, MinDamage: 0.0, MaxRadius: 2.0, MaxDepth: 3.0, MaxDamage: 15.0, MinDepth: 0.5, MinRadius: 0.5 } in Excalibur, { MinDamage: 0.0, MaxDamage: 15.0, MinDepth: 0.5, MaxDepth: 3.0, MinRadius: 0.5, MaxRadius: 2.0, Sharpness: 0.25 } in Genesis, Jupiter, { MaxDamage: 15.0, MaxDepth: 3.0, MinRadius: 0.5, Sharpness: 0.25, MinDepth: 0.5, MaxRadius: 2.0, MinDamage: 0.0 } in Roboto.<br/>
		/// </remarks>
		IImpactProperties Deformation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpulseMultiplier: 'Float32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 1.0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		float ImpulseMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinTumbleDamage: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 15.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float MinTumbleDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TumbleDamageMultiplier: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 5.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float TumbleDamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
