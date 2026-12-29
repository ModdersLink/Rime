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
	/// FormationSpacingDataSet, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFormationSpacingDataSet
	{
		/// <remarks>
		/// SpacingData: 'Vec2' in Madden25, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: { x: 1.4, y: 1.5 } in Madden25, Madden26.<br/>
		/// </remarks>
		IVec2 SpacingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FormationClass: 'SetClass' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		SetClass FormationClass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
