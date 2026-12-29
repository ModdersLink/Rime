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
	/// ContextSystemParameter, declared in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IContextSystemParameter :
		IDataContainer
	{
		/// <remarks>
		/// TypeName: 'CString' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in FC25, Genesis, Madden25, Roboto, Talladega, none in FC26, Madden26.<br/>
		/// Default: "unnamed" in Genesis, Madden26, Roboto.<br/>
		/// </remarks>
		string TypeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullEnumName: 'CString' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in FC25, Genesis, Madden25, Roboto, Talladega, none in FC26, Madden26.<br/>
		/// Default: "unnamed" in Genesis, Madden26, Roboto.<br/>
		/// </remarks>
		string FullEnumName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterType: 'ContextParameterType' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Genesis, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in Genesis, Madden26, Roboto.<br/>
		/// </remarks>
		ContextParameterType ParameterType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
