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
	/// UICoreStatInfo, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IUICoreStatInfo :
		IAsset
	{
		/// <remarks>
		/// StatKey: 'StatKey' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// </remarks>
		IStatKey StatKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Function: 'ExpressionFunctionTypeInfoAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IExpressionFunctionTypeInfoAsset? Function
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
