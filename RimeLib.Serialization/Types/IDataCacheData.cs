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
	/// DataCacheData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IDataCacheData :
		IAbstractDataCacheData
	{
		/// <remarks>
		/// SubDataCache: 'DataCacheData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IDataCacheData? SubDataCache
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataCacheName: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string DataCacheName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Values: 'DataCacheValueTemplateData[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IDataCacheValueTemplateData> Values
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
