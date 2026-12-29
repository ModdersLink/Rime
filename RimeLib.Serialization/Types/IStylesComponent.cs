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
	/// StylesComponent, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IStylesComponent :
		IEcsComponent
	{
		/// <remarks>
		/// OverridesAsset: 'OverridesAsset' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IOverridesAsset? OverridesAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComponentStyles: 'ComponentStyle[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IComponentStyle?> ComponentStyles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Overrides: 'StyledPropertyOverrideMetaPropertyData[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IStyledPropertyOverrideMetaPropertyData> Overrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimeOverrides: 'StyledPropertyOverride[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IStyledPropertyOverride> RuntimeOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
