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
	/// SkillConnectionLine, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface ISkillConnectionLine
	{
		/// <remarks>
		/// Prerequisites: 'GenericPrerequisiteSet' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IGenericPrerequisiteSet? Prerequisites
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// End: 'Vec2' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVec2 End
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Start: 'Vec2' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVec2 Start
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
