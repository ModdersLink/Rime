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
	/// GameVarData, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IGameVarData :
		IDataContainer
	{
		/// <remarks>
		/// Name: 'CString' in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Madden26, LayoutImmutable in FC25, Genesis, Madden25, Roboto, Talladega.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Roboto, Talladega.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parameters: 'CString[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<string> Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterHashes: 'UInt32[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<uint> ParameterHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Value: 'Int32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, Blittable | LayoutImmutable in FC25, Genesis, Madden25, Roboto, Talladega.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Roboto, Talladega.<br/>
		/// </remarks>
		int Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameHash: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Madden26, Blittable | LayoutImmutable in FC25, Genesis, Madden25, Roboto, Talladega.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Genesis, Madden25, Roboto, Talladega.<br/>
		/// </remarks>
		uint NameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
