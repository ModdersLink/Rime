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
	/// Vector3Provider_NavProbe, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IVector3Provider_NavProbe :
		IVector3Provider
	{
		/// <remarks>
		/// PathfindingLayer: 'IntegerProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IIntegerProvider? PathfindingLayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Origin: 'Vector3Provider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IVector3Provider? Origin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Direction: 'Vector3Provider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IVector3Provider? Direction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistance: 'FloatProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFloatProvider? MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
