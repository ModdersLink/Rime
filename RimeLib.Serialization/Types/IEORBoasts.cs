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
	/// EORBoasts, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IEORBoasts :
		IDataContainer
	{
		/// <summary>
		/// The type of EORBoasts.BoastData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IEORBoast&gt;: 'EORBoast[]' from PVZGW2.<br/>
		/// IList&lt;IUIEORBoast&gt;: 'UIEORBoast[]' from PVZGW3.<br/>
		/// </remarks>
		public union BoastDataUnion(IList<IEORBoast>, IList<IUIEORBoast>);

		/// <remarks>
		/// BoastData: 'EORBoast[]' in PVZGW2, 'UIEORBoast[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		BoastDataUnion BoastData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
