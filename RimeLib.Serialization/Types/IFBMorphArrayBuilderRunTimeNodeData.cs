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
	/// FBMorphArrayBuilderRunTimeNodeData, declared in FC25, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden26.<br/>
	/// </remarks>
	public interface IFBMorphArrayBuilderRunTimeNodeData :
		IFBMorphNodeData
	{
		/// <remarks>
		/// OutputField: 'FBMorphDynamicField' in FC25, FC26, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden26.<br/>
		/// Default: { Data: null, Hash: 0 } in FC25, FC26, Madden26.<br/>
		/// </remarks>
		IFBMorphDynamicField OutputField
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DesiredRuntimeType: 'TypeRef' in FC25, FC26, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26, Madden26.<br/>
		/// </remarks>
		TypeRef DesiredRuntimeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputFields: 'FBMorphDynamicField[]' in FC25, FC26, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden26.<br/>
		/// </remarks>
		IList<IFBMorphDynamicField> InputFields
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
