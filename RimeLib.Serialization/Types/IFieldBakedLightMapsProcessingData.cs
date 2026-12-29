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
	/// FieldBakedLightMapsProcessingData, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFieldBakedLightMapsProcessingData
	{
		/// <remarks>
		/// BakedVisibilityProcessingShaderName: 'CString' in FC25, FC26, Madden25.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in FC26.<br/>
		/// Default: "" in FC25, FC26, Madden25.<br/>
		/// </remarks>
		string BakedVisibilityProcessingShaderName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchMaterialName: 'CString' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		string PitchMaterialName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnlightenProcessingShaderName: 'CString' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		string EnlightenProcessingShaderName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Valid: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool Valid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BakedVisibilityProcessingInstanceKey: 'UInt64' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		ulong BakedVisibilityProcessingInstanceKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnlightenProcessingInstanceKey: 'UInt64' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC26, Madden26.<br/>
		/// </remarks>
		ulong EnlightenProcessingInstanceKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
