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
	/// ArrayIndexerSourceData, declared in Casablanca, Pamplona, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Pamplona, Tunguska.<br/>
	/// Default of ProcessorData.EvaluatorInput: 1 in Casablanca, Pamplona, Tunguska.<br/>
	/// </remarks>
	public interface IArrayIndexerSourceData :
		IProcessorData
	{
		/// <remarks>
		/// IndexStorageParam: 'EffectParameter' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: none in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		IEffectParameter? IndexStorageParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnRateStorageParam: 'EffectParameter' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: none in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		IEffectParameter? SpawnRateStorageParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IndexSelectionMethod: 'ArrayIndexerSourceIndexSelection' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: 0 in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		ArrayIndexerSourceIndexSelection IndexSelectionMethod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxArrayIndex: 'UInt32' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: 0 in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		uint MaxArrayIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
