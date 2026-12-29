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
	/// BoxOfficeEventSystemDescription, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IBoxOfficeEventSystemDescription :
		IAsset
	{
		/// <remarks>
		/// ParameterDescriptions: 'BoxOfficeParameterDescription[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IBoxOfficeParameterDescription?> ParameterDescriptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventSystemName: 'CString' in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Madden26, LayoutImmutable in FC25, Genesis, Madden25, Roboto, Talladega.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Roboto, Talladega.<br/>
		/// </remarks>
		string EventSystemName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventDescriptions: 'BoxOfficeEventDescription[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IBoxOfficeEventDescription?> EventDescriptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventSystemId: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, Blittable | LayoutImmutable in FC25, Genesis, Madden25, Roboto, Talladega.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Roboto, Talladega.<br/>
		/// </remarks>
		uint EventSystemId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreateGlobalEventTypes: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25.<br/>
		/// </remarks>
		bool CreateGlobalEventTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
