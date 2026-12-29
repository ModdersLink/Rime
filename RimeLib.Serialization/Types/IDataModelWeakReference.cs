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
	/// DataModelWeakReference, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDataModelWeakReference
	{
		/// <remarks>
		/// InternalReference: 'DataModelReference' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { DefaultValue: null, ValueContext: 0 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDataModelReference InternalReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Proxy: 'DataModelWeakReferenceAsset' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDataModelWeakReferenceAsset? Proxy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
