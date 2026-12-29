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
	/// ContextDataFile, declared in FC25, FC26, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IContextDataFile :
		IAsset
	{
		/// <remarks>
		/// ConditionRefList: 'ConditionReference[]' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IConditionReference?> ConditionRefList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Contexts: 'ContextData[]' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IContextData?> Contexts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Groups: 'ContextDataGroup[]' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IContextDataGroup?> Groups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterRefList: 'ContextParameterReference[]' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IContextParameterReference?> ParameterRefList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxContextGroupCount: 'UInt32' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		uint MaxContextGroupCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
