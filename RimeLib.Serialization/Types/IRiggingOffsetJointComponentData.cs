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
	/// RiggingOffsetJointComponentData, declared in Beyond, Excalibur, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IRiggingOffsetJointComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// OffsetJointData: 'RiggingOffsetJointOffsetJointData[]' in Beyond, Excalibur, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IRiggingOffsetJointOffsetJointData> OffsetJointData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadId: 'Int32' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		int HeadId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
