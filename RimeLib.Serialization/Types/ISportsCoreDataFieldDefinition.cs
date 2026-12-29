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
	/// SportsCoreDataFieldDefinition, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISportsCoreDataFieldDefinition :
		IDataContainer
	{
		/// <remarks>
		/// DataFields: 'SportsCoreDataFieldDefinition[]' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ISportsCoreDataFieldDefinition?> DataFields
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldName: 'CString' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden25.<br/>
		/// </remarks>
		string FieldName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IndexFieldName: 'CString' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden25.<br/>
		/// </remarks>
		string IndexFieldName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArrayAsOutput: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25.<br/>
		/// </remarks>
		bool ArrayAsOutput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
