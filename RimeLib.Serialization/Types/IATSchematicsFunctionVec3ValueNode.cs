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
	/// ATSchematicsFunctionVec3ValueNode, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IATSchematicsFunctionVec3ValueNode :
		IATValueNode
	{
		/// <summary>
		/// The type of ATSchematicsFunctionVec3ValueNode.Vec3ValueDelegate, which differs between games.
		/// </summary>
		/// <remarks>
		/// ATVec3ValueDelegate: 'ATVec3ValueDelegate' from Beyond, Excalibur, FC26, Morrison, Talladega.<br/>
		/// _type_0x130a68c0: '_type_0x130a68c0' from Dingo.<br/>
		/// _type_0x8dc60648: '_type_0x8dc60648' from Dingo_1.0.32.5.<br/>
		/// IFunctionDelegateRef: 'FunctionDelegateRef' from Roboto.<br/>
		/// </remarks>
		public union Vec3ValueDelegateUnion(ATVec3ValueDelegate, _type_0x130a68c0, _type_0x8dc60648, IFunctionDelegateRef);

		/// <remarks>
		/// Vec3ValueDelegate: 'ATVec3ValueDelegate' in Beyond, Excalibur, FC26, Morrison, Talladega, '_type_0x130a68c0' in Dingo, '_type_0x8dc60648' in Dingo_1.0.32.5, 'FunctionDelegateRef' in Roboto.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC26, Morrison, Roboto, Talladega.<br/>
		/// Default: { TypeInfo: null } in Roboto.<br/>
		/// </remarks>
		Vec3ValueDelegateUnion Vec3ValueDelegate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
