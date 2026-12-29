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
	/// MaterialFilteredShaderParameterEntityData, declared in FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IMaterialFilteredShaderParameterEntityData :
		IEntityData
	{
		/// <remarks>
		/// Materials: 'ShaderParametersSet[]' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IShaderParametersSet> Materials
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoApply: 'Boolean' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: true in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		bool AutoApply
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSecondaryLane: 'Boolean' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: false in FC26.<br/>
		/// </remarks>
		bool UseSecondaryLane
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
