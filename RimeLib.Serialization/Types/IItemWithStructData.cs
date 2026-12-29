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
	/// ItemWithStructData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IItemWithStructData :
		IItemData
	{
		/// <remarks>
		/// TestStruct: 'TestStruct' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { StructFloat: 0.0, StructString: "", StructInt: 5, AnotherItemRef: null, SubStruct: { StructString: "" } } in Genesis.<br/>
		/// </remarks>
		ITestStruct TestStruct
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestStructArray: 'TestStruct[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<ITestStruct> TestStructArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntArray: 'Int32[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<int> IntArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
