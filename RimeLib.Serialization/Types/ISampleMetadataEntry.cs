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
	/// SampleMetadataEntry, declared in FC25, FC26, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface ISampleMetadataEntry
	{
		/// <remarks>
		/// Values: 'Int32[]' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<int> Values
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Keys: 'CString[]' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<string> Keys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariationId: 'UInt32' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		uint VariationId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntryCount: 'UInt32' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		uint EntryCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
