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
	/// EvasionTweakVec3, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IEvasionTweakVec3
	{
		/// <remarks>
		/// NonTweakableValue: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 1.0, Y: 1.0, Z: 1.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 NonTweakableValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TweakableValue: 'TweakableVec3' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0, TweakableVec3AggregateReference: { Item: null } } in Glacier.<br/>
		/// </remarks>
		ITweakableVec3 TweakableValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValueType: 'EvasionTweakType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1 in Glacier.<br/>
		/// </remarks>
		EvasionTweakType ValueType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
