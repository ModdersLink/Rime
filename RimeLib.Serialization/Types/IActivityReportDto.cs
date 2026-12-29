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
	/// ActivityReportDto, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact.<br/>
	/// </remarks>
	public interface IActivityReportDto
	{
		/// <remarks>
		/// name: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "Report" in Contact.<br/>
		/// </remarks>
		string name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// options: 'ActivityOptionBase' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IActivityOptionBase? options
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// activities: 'ActivityDto[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IActivityDto> activities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
