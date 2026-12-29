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
	/// SentenceGolferDataEntry, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Talladega.<br/>
	/// </remarks>
	public interface ISentenceGolferDataEntry
	{
		/// <remarks>
		/// GolferName: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string GolferName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SentenceGolferValue: 'SentenceGolferData' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Gender: 0, FullName: 0, FirstName: 0, LastName: 0 } in Talladega.<br/>
		/// </remarks>
		ISentenceGolferData SentenceGolferValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
