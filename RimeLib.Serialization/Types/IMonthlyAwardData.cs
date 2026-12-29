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
	/// MonthlyAwardData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IMonthlyAwardData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// monthlyAwards: 'MonthlyAward[]' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IList<IMonthlyAward> monthlyAwards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
