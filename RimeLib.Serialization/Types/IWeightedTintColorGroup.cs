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
	/// WeightedTintColorGroup, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Pamplona.<br/>
	/// </remarks>
	public interface IWeightedTintColorGroup
	{
		/// <remarks>
		/// TintColor: 'CrowdTintColorGroup' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { TintColorR: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, TintColorG: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, TintColorB: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } } in Pamplona.<br/>
		/// </remarks>
		ICrowdTintColorGroup TintColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Weight: 'Int32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 1 in Pamplona.<br/>
		/// </remarks>
		int Weight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidSkinTones: 'AppearanceCullTag[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IAppearanceCullTag?> AvoidSkinTones
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
