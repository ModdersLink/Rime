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
	/// GameVarInput, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IGameVarInput :
		IDataContainer
	{
		/// <remarks>
		/// GameVarNameHash: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Talladega.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Talladega.<br/>
		/// </remarks>
		uint GameVarNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyId: 'Int32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		int PropertyId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SystemName: 'CString' in Roboto.<br/>
		/// Flags: LayoutImmutable in Roboto.<br/>
		/// Default: "" in Roboto.<br/>
		/// </remarks>
		string SystemName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
