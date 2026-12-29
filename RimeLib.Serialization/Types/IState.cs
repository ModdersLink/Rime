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
	/// State, declared in Glacier, Kingston, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston, Roboto.<br/>
	/// </remarks>
	public interface IState :
		IDataContainer
	{
		/// <summary>
		/// The type of State.DebugX, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Roboto.<br/>
		/// </remarks>
		public union DebugXUnion(float, int);

		/// <summary>
		/// The type of State.DebugY, which differs between games.
		/// </summary>
		/// <remarks>
		/// float: 'Float32' from Glacier, Kingston.<br/>
		/// int: 'Int32' from Roboto.<br/>
		/// </remarks>
		public union DebugYUnion(float, int);

		/// <remarks>
		/// StateName: 'CString' in Glacier, Kingston, Roboto.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston, Roboto.<br/>
		/// Default: "" in Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		string StateName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnEnterEvent: 'CString' in Glacier, Kingston, Roboto.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston, Roboto.<br/>
		/// Default: "" in Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		string OnEnterEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnLeaveEvent: 'CString' in Glacier, Kingston, Roboto.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston, Roboto.<br/>
		/// Default: "" in Glacier, Kingston, Roboto.<br/>
		/// </remarks>
		string OnLeaveEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugX: 'Float32' in Glacier, Kingston, 'Int32' in Roboto.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston, Roboto.<br/>
		/// Default: 0.0 in Glacier, Kingston, 0 in Roboto.<br/>
		/// </remarks>
		DebugXUnion DebugX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugY: 'Float32' in Glacier, Kingston, 'Int32' in Roboto.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston, Roboto.<br/>
		/// Default: 0.0 in Glacier, Kingston, 0 in Roboto.<br/>
		/// </remarks>
		DebugYUnion DebugY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
