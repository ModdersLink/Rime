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
	/// GrassSurfaceGridMapData, declared in Beyond, FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IGrassSurfaceGridMapData
	{
		/// <remarks>
		/// ProcessingShaderName: 'CString' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, FC25, Madden25, Talladega, none in FC26, Madden26.<br/>
		/// Default: "" in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		string ProcessingShaderName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GridMapType: 'GrassGridMapType' in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 59471855 in Beyond, FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		GrassGridMapType GridMapType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExpressionInstanceKey: 'UInt64' in FC26, Madden26.<br/>
		/// Flags: Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC26, Madden26.<br/>
		/// </remarks>
		ulong ExpressionInstanceKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
