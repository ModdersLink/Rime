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
	/// DataProviderEntryListTemplate, declared in Beyond, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IDataProviderEntryListTemplate :
		ITemplate
	{
		/// <remarks>
		/// DataProviderEntries: 'DataProviderEntry[]' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IList<IDataProviderEntry?> DataProviderEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasDataProviderEntries: 'Boolean' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison, Blittable in Glacier, Madden26.<br/>
		/// Default: false in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool HasDataProviderEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppendDataProviderEntries: 'Boolean' in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Madden25, Morrison, Blittable in Glacier, Madden26.<br/>
		/// Default: false in Beyond, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool AppendDataProviderEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
