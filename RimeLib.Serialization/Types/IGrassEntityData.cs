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
	/// GrassEntityData, declared in Beyond, FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IGrassEntityData :
		IGameComponentEntityData
	{
		/// <remarks>
		/// Surfaces: 'GrassSurfaceData[]' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IGrassSurfaceData?> Surfaces
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GibsModeOverride: 'GibsModeOverride' in FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 6 in FC26, Madden25.<br/>
		/// </remarks>
		GibsModeOverride GibsModeOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GridMapLightingSupportGibsEnable: 'Boolean' in FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: true in FC26, Madden25.<br/>
		/// </remarks>
		bool GridMapLightingSupportGibsEnable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PatchWidthScale: 'QualityScalableFloat' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Low: 1.0, Medium: 1.0, High: 1.0, Ultra: 1.0 } in Talladega.<br/>
		/// </remarks>
		IQualityScalableFloat PatchWidthScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
