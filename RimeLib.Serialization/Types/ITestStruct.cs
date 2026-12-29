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
	/// TestStruct, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Genesis.<br/>
	/// </remarks>
	public interface ITestStruct
	{
		/// <remarks>
		/// StructFloat: 'Float32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0.0 in Genesis.<br/>
		/// </remarks>
		float StructFloat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StructString: 'CString' in Genesis.<br/>
		/// Flags: LayoutImmutable in Genesis.<br/>
		/// Default: "" in Genesis.<br/>
		/// </remarks>
		string StructString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StructInt: 'Int32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 5 in Genesis.<br/>
		/// </remarks>
		int StructInt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnotherItemRef: 'AnotherItemData' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IAnotherItemData? AnotherItemRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubStruct: 'SubStruct' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// Default: { StructString: "" } in Genesis.<br/>
		/// </remarks>
		ISubStruct SubStruct
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
