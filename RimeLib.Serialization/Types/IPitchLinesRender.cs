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
	/// PitchLinesRender, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IPitchLinesRender :
		ISystemSettings
	{
		/// <remarks>
		/// GoalNetColor: 'Vec4' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: { x: 1.0, y: 0.0, z: 0.0, w: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		IVec4 GoalNetColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunoffColor: 'Vec4' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0, w: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		IVec4 RunoffColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineColor: 'Vec4' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | Homogeneous | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in FC25, { x: 0.8, y: 0.8, z: 0.8, w: 0.8 } in FC26.<br/>
		/// </remarks>
		IVec4 LineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideGoalNetSize: 'Int32' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int OverrideGoalNetSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DotRadius: 'Float32' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: 0.1 in FC25, FC26.<br/>
		/// </remarks>
		float DotRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverridePitchStyle: 'Int32' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int OverridePitchStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YBase: 'Float32' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: 0.0 in FC25, 0.014 in FC26.<br/>
		/// </remarks>
		float YBase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableRunoff: 'Boolean' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool EnableRunoff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFutsalExtraPenaltySpots: 'Boolean' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool EnableFutsalExtraPenaltySpots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableGoalNets: 'Boolean' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool EnableGoalNets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverridePitchSize: 'Boolean' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool OverridePitchSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SolidDots: 'Boolean' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool SolidDots
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableText: 'Boolean' in FC25, FC26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, AlwaysPersist | Blittable | Exposed in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool EnableText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
